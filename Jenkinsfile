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
    command: ["/busybox/cat"]
    tty: true
    volumeMounts:
    - name: docker-config
      mountPath: /kaniko/.docker
  volumes:
  - name: docker-config
    secret:
      secretName: dockerhub-creds
      items:
        - key: .dockerconfigjson
          path: config.json  # Forces the file to be named 'config.json'
"""
    }
  }
  stages {
    stage('Build & Push') {
      steps {
        container('kaniko') {
          sh """
          /kaniko/executor --context=\${WORKSPACE} \
            --dockerfile=Dockerfile \
            --destination=mubashirjamy/googlebooks:\${BUILD_NUMBER}
          """
        }
      }
    }
  }
}
