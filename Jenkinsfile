pipeline {
  agent {
    kubernetes {
      yaml """
apiVersion: v1
kind: Pod
spec:
  containers:
  - name: kaniko
    image: gcr.io/kaniko-project/executor:debug
    imagePullPolicy: IfNotPresent
    command: ["/busybox/cat"]
    tty: true
    resources:
      requests:
        cpu: "500m"
        memory: "1Gi"
      limits:
        cpu: "1"
        memory: "2Gi"
    volumeMounts:
    - name: docker-config
      mountPath: /kaniko/.docker
  volumes:
  - name: docker-config
    secret:
      secretName: dockerhub-creds
      items:
        - key: .dockerconfigjson
          path: config.json
"""
    }
  }
  stages {
    stage('Build & Push') {
      steps {
        container('kaniko') {
          // 'sleep' helps stabilize the websocket connection in Docker Desktop
          // and using ${WORKSPACE} ensures kaniko finds your checked-out code
          sh """
          sleep 10
          /kaniko/executor \
            --context=${WORKSPACE} \
            --dockerfile=Dockerfile \
            --destination=mubashirjamy/googlebooks:${BUILD_NUMBER} \
            --destination=mubashirjamy/googlebooks:latest
          """
        }
      }
    }
  }
  post {
    success {
      echo "Build and Push successful for version ${BUILD_NUMBER}"
    }
    failure {
      echo "Build failed. Check if the 'dockerhub-creds' secret is correct and the Kaniko container has internet access."
    }
  }
}